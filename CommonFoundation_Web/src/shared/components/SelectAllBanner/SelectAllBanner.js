/* eslint-disable jsx-a11y/no-static-element-interactions */
/* eslint-disable jsx-a11y/click-events-have-key-events */
/* eslint-disable jsx-a11y/anchor-is-valid */
import React, { useState, useEffect } from "react";
import { Col, Row, Collapse } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { systemActions } from "../../../redux/actions";

const SelectAllBanner = (props) => {
  const { t } = useTranslation("common");

  const [everythingSelected, SetEverythingSelected] = useState(false);

  useEffect(() => {
    if (!props.isEverythingSelected) SetEverythingSelected(false);
  }, [props.isEverythingSelected]);

  // eslint-disable-next-line no-constant-condition
  return props.total > props.currentPageItemCount || true ? (
    <Row>
      <Col md={12} lg={12}>
        <Collapse
          isOpen={props.areAllRowsSelected || props.selectedRows.length > 0}
          className="collapse__content"
        >
          <blockquote className="blockquote blockquote-mb">
            <p className="mb-0 selection d-inline">
              {!everythingSelected ? (
                <React.Fragment>
                  {props.selectedRows.length} {t("items_are_selected")}.
                  <a
                    className=" ml-2 selectAll"
                    onClick={() => {
                      SetEverythingSelected(true); // to show the clear options
                      props.toggleEverythingSelected(true); // to store in state that everything is selected
                      props.allRowsCheckBoxToggler(true); // to uncheck all the checkboxes
                    }}
                    type="button"
                  >
                    {props.total > props.currentPageItemCount
                      ? `${t("select_all")} ${props.total} ${t("items")}`
                      : ""}
                  </a>
                </React.Fragment>
              ) : (
                <React.Fragment>
                  {t("all")} {props.total} {t("items_are_selected")}.
                </React.Fragment>
              )}
              <a
                className="ml-2 clearSelection"
                onClick={() => {
                  SetEverythingSelected(false); // to hide the clear option
                  props.allRowsCheckBoxToggler(false); // to uncheck all the checkboxes
                  props.toggleEverythingSelected(false); // to uncheck in state that everything is unselected
                }}
                type="button"
              >
                {t("clear_selection")}
              </a>
            </p>
          </blockquote>
        </Collapse>
      </Col>
    </Row>
  ) : (
    ""
  );
};

const mapStateToProps = (state) => ({
  areAllRowsSelected: state.system.isSelectAll,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
  isEverythingSelected: state.system.everythingSelected,
  selectedRows: state.system.selectedRows,
});

const mapDispatchToProps = (dispatch) => ({
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
  clearSelectedRows: () => dispatch(systemActions.clearSelectedRows()),
});

export default connect(mapStateToProps, mapDispatchToProps)(SelectAllBanner);
