import React, { useEffect, useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button, Label } from "reactstrap";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { servicePointsActions } from "../../../Redux/Actions";
import Protect from "../../../../../shared/components/RBAC-HOC/Wrapper";

const CatalogueConfigurationTab = (props) => {
  const { t } = useTranslation("common");

  const [selectedCatalogue, setSelectedCatalogue] = useState(
    props.model.messageCatalogue
  );

  useEffect(() => {
    if (selectedCatalogue) {
      props.setSelectedCatalogue(selectedCatalogue);
    }
    // eslint-disable-next-line
  }, [selectedCatalogue]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height">
            <div className="col-12 multi-select-height px-1">
              <Label>{t("catalogue_configuration")}</Label>
              {/* <span className="required-class"> *</span> */}
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_catalogue_configuration"
              >
                <Select
                  name="catalogueConfigurationId"
                  options={props.allCatalogueConfiguration}
                  value={selectedCatalogue}
                  onChange={setSelectedCatalogue}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className="react-select"
                  placeholder={t("select")}
                  classNamePrefix="react-select"
                  isDisabled={props.model.disabled}
                />
              </Protect>
            </div>
          </div>
          <hr />
          <Button
            type="button"
            color="success"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
            onClick={props.nextTab}
          >
            <p>
              {t("next")} <ChevronRightIcon />
            </p>
          </Button>
        </Col>
      </Row>
    </Container>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    allCatalogueConfiguration:
      state.catalogueConfiguration.allCatalogueConfiguration,
    selectedCatalogue: state.totalCareServicePoints.selectedCatalogue,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setSelectedCatalogue: (data) =>
      dispatch(servicePointsActions.setSelectedCatalogue(data)),
  };
};

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(CatalogueConfigurationTab);
