import React, { useEffect, useState } from "react";
import Select from "react-select";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import { filterTypesConstant } from "../../../Constants";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { allSharedComponents, customToast } from "../../../../../shared";

//You can extract any shared component needed from here.
const { Protect, ReactTableWithoutPagination } = allSharedComponents;

let SelectedRows = [];

const PublicHolidays = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");
  const { gridData, gridAllData, setGridData, toggle } = props;

  const [isSelected, setIsSelected] = useState(true);
  const [uniqueValues, setUniqueValues] = useState([]);

  const tableConfiguration = {
    actionColumn: false,
    edit: false,
    delete: false,
    view: false,
    checkboxColumn: true,
    filter: true,
    stable: true,
  };

  const headers = [
    {
      id: "name",
      Header: t("name"),
      accessor: "summary",
      type: filterTypesConstant.TEXT,
    },
    {
      id: "date",
      Header: t("date"),
      accessor: "start.date",
      type: filterTypesConstant.DATE,
    },
  ];

  const setSelectedRows = (data) => {
    if (isSelected) SelectedRows = data;
  };

  const resetModalData = () => {
    SelectedRows = [];
    setIsSelected(false);
  };

  const handleSubmit = () => {
    if (SelectedRows.length < 1) {
      customToast(t("select_public_holiday"), toast.TYPE.ERROR);
      return;
    }

    let updatedValues = [];
    gridAllData.forEach((x) => {
      if (SelectedRows.includes(x.id)) {
        updatedValues.push({
          id: x.id,
          name: x.summary,
          date: x.start.date,
          stable: true,
        });
      }
    });

    updatedValues = [...updatedValues, ...gridData];

    const uniqueValues = gridAllData.filter((f) =>
      updatedValues.every((u) => u.id !== f.id)
    );

    setUniqueValues(uniqueValues);
    setGridData(updatedValues);

    toggle(false);
    resetModalData();
  };

  useEffect(() => {
    let uniqueValues = [];
    if (gridData.length > 0) {
      uniqueValues = gridAllData.filter((f) =>
        [...gridData].every((u) => u.id !== f.id)
      );
      setUniqueValues(uniqueValues);
    } else {
      setUniqueValues(gridAllData);
    }
    //eslint-disable-next-line
  }, [gridData, gridAllData]);

  return (
    <Container>
      <Row>
        <Col>
          <Select
            name="countryId"
            options={props.country}
            value={props.selectedCountry}
            onChange={(e) => {
              props.setSelectedCountry(e);
            }}
            maxMenuHeight={200}
            getOptionLabel={(x) => x.label}
            getOptionValue={(x) => x.id}
            className="react-select z-index-1"
            placeholder={t("select_country")}
            classNamePrefix="react-select"
          />
          <div className="h-20rem scrollable">
            <ReactTableWithoutPagination
              nestedModal
              columns={[...headers]}
              data={[...uniqueValues]}
              tableConfiguration={tableConfiguration}
              setSelectedMachineRows={setSelectedRows}
            />
          </div>
          <hr />
          <Protect itemType={SCREEN_ELEMENT_TYPES.BUTTON} itemName="btn_submit">
            <Button
              type="submit"
              className="submit-button"
              color="success"
              onClick={() => {
                handleSubmit();
              }}
            >
              {t("submit")}
            </Button>
          </Protect>
        </Col>
      </Row>
    </Container>
  );
};

export default PublicHolidays;
